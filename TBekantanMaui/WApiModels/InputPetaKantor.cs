using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels
{
    public class InputPetaKantor
    {
        public string[] dataKantor { get; set; }

        public InputPetaKantor(string nama) 
        { 
            dataKantor = nama.Split(',', StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
