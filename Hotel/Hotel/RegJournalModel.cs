using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    class RegJournalModel
    {
        [DisplayName("ID регистрационного журнала")]
        public int Id_Journal { get; set; }

        [DisplayName("Время регистрации")]
        public string Reg_Time { get; set; }

        [DisplayName("ID постояльца")]
        public int Id_Roomer { get; set; }

        [DisplayName("№ комнаты")]
        public int Num_Room { get; set; }

        [DisplayName("Дата въезда")]
        public string Entry { get; set; }

        [DisplayName("Дата выезда")]
        public string Departure { get; set; }
    }
}
