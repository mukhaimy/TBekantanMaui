using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// using UploadImageApp.Model;
using TBekantanMaui.Models;
using SkiaSharp;
using Newtonsoft.Json;
using TBekantanMaui.WApiModels.nominatim;

// namespace UploadImageApp.Services
namespace TBekantanMaui.Services
{
    public class UploadImage
    {
        #region Image With Location Caption
        
        /// <summary>
        /// Take picture from camera With Location and Location Name
        /// </summary>
        /// <returns></returns>
        public async Task<Stream> CapturePhotoWithLocationAsync(string text)
        {
            try
            {
                var img = await this.CapturePhotoAsync();
                if (img == null)
                {
                    return null;
                }

                Stream outStream = await ProcessLocationText(img, text);

                return outStream;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        private List<string> SplitByLength(string inputString, int maxlen)
        {
            var result = new List<string>();
            string[] words = inputString.Split(' ');

            int currentLength = 0;
            string currentSegment = "";

            foreach (string word in words)
            {
                if (currentLength + word.Length + 1 <= maxlen)
                {
                    currentSegment += word + " ";
                    currentLength += word.Length + 1;
                }
                else
                {
                    // Console.WriteLine(currentSegment.Trim());
                    result.Add(currentSegment.Trim());
                    currentSegment = word + " ";
                    currentLength = word.Length + 1;
                }
            }

            if (!string.IsNullOrEmpty(currentSegment))
            {
                // Console.WriteLine(currentSegment.Trim());
                result.Add(currentSegment.Trim());
            }

            return result;
        }

        public async Task<Stream> ProcessLocationText(FileResult img, string text)
        {
            System.IO.Stream imgStream = await img.OpenReadAsync();

            SKBitmap originalBitmap;
            using (SKManagedStream skStream = new SKManagedStream(imgStream))
            {
                originalBitmap = SKBitmap.Decode(skStream);
            }
            int newHeight = 800; // The new height for the resized image
            double ratio = (double)newHeight / originalBitmap.Height;
            double newdWidth = originalBitmap.Width * ratio;
            int newWidth = (int)newdWidth; // The new width for the resized image

            SKBitmap editedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), SKFilterQuality.High);
            
            
            // // --- Tambahkan Text dan Backgroud hitam            
            string[] textInLine = text.Split("##", StringSplitOptions.RemoveEmptyEntries);
            double textdSplitLen = (double)newWidth * (70.0 / 525.0);
            int textSplitLen = (int)textdSplitLen;
            using (SKCanvas canvas = new SKCanvas(editedBitmap))
            {
                #region Buat box hitam
                SKPaint blackPaint = new SKPaint { Color = SKColors.Black };
                canvas.DrawRect(0, 670, newWidth, 130, blackPaint);
                #endregion

                #region Tambah Tulisan

                // Define the text properties
                SKFont font = new SKFont(SKTypeface.Default);
                SKPaint paint = new SKPaint
                {
                    Color = SKColors.White,
                    TextSize = 16
                };

                int textYPost = 684;
                
                foreach (var itemText in textInLine)
                {
                    if (itemText.Length > textSplitLen)
                    {
                        List<string> splitText = SplitByLength(itemText, textSplitLen);
                        foreach (var itemSplit in splitText)
                        {
                            SKPoint position = new SKPoint(22, textYPost);
                            canvas.DrawText(itemSplit, position, paint);
                            textYPost += 21;
                        }
                    }
                    else
                    {
                        SKPoint position = new SKPoint(22, textYPost);
                        canvas.DrawText(itemText, position, paint);
                        textYPost += 21;
                    } 
                }

                #endregion

            }

            MemoryStream finalImgStream = new MemoryStream();
            using (SKData encodedData = editedBitmap.Encode(SKEncodedImageFormat.Jpeg, 95))
            {
                encodedData.SaveTo(finalImgStream);
                finalImgStream.Position = 0;
            }
            return finalImgStream;
        }

        #endregion


        /// <summary>
        /// Take picture from camera
        /// </summary>
        /// <returns></returns>
        public async Task<FileResult> CapturePhotoAsync()
        {
            try
            {
                //var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                //{
                //    Title = "Please a pick photo"
                //});
                var result = await MediaPicker.Default.CapturePhotoAsync();
                return result;
                //if (result.ContentType == "image/png" ||
                //    result.ContentType == "image/jpeg" ||
                //    result.ContentType == "image/jpg")
                //    return result;
                //else
                //    await App.Current.MainPage.DisplayAlert("Error Type Image", "Please choose a new image", "Ok");
                //return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Open Media Picker
        /// </summary>
        /// <returns></returns>
        public async Task<FileResult> OpenMediaPickerAsync()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Please a pick photo"
                });

                if (result.ContentType == "image/png" ||
                    result.ContentType == "image/jpeg" ||
                    result.ContentType == "image/jpg")
                    return result;
                else
                    await App.Current.MainPage.DisplayAlert("Error Type Image", "Please choose a new image", "Ok");

                return null;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Convert FileResult to Stream
        /// </summary>
        /// <param name="fileResult">FileResult</param>
        /// <returns>Stream</returns>
        public async Task<Stream> FileResultToStream(FileResult fileResult)
        {
            if(fileResult == null)
                return null;

            return await fileResult.OpenReadAsync();
        }

        /// <summary>
        /// Convert byte[] to Stream
        /// </summary>
        /// <param name="bytes">byte[]</param>
        /// <returns>Stream</returns>
        public Stream ByteArrayToStream(byte[] bytes)
        {
            return new MemoryStream(bytes);
        }

        /// <summary>
        /// Convert byte[] to string
        /// </summary>
        /// <param name="bytes">byte[]</param>
        /// <returns>string</returns>
        public string ByteToBase64String(byte[] bytes)
        {
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Convert string to byte[]
        /// </summary>
        /// <param name="text">string</param>
        /// <returns>byte[]</returns>
        public byte[] Base64StringToByte(string text)
        {
            return Convert.FromBase64String(text);
        }

        /// <summary>
        /// Upload a image
        /// </summary>
        /// <param name="fileResult">FileResult</param>
        /// <returns>ImageFile class</returns>
        public async Task<ImageFile> Upload(FileResult fileResult)
        {
            byte[] bytes;

            try
            {
                using (var ms = new MemoryStream())
                {
                    var stream = await FileResultToStream(fileResult);
                    stream.CopyTo(ms);
                    bytes = ms.ToArray();
                }

                return new ImageFile
                {
                    byteBase64 = ByteToBase64String(bytes),
                    ContentType = fileResult.ContentType,
                    FileName = fileResult.FileName
                };
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        private string ConvertStreamToBase64(Stream stream)
        {
            // Read the content of the Stream into a byte array
            byte[] byteArray;
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                byteArray = memoryStream.ToArray();
            }

            // Convert the byte array to Base64 string
            string base64String = Convert.ToBase64String(byteArray);

            return base64String;
        }

        /// <summary>
        /// Upload a image
        /// </summary>
        /// <param name="fileResult">FileResult</param>
        /// <returns>ImageFile class</returns>
        public ImageFile UploadFromStream(Stream imageStream, string contentType, string filename)
        {            
            try
            {
                ImageFile ofile = new ImageFile()
                {
                    byteBase64 = ConvertStreamToBase64(imageStream),
                    ContentType = contentType,
                    FileName = filename
                };             

                return ofile;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
