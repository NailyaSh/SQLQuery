using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    class AdminModel
    {
        [DisplayName("ID администратора")]
        public int Id_Admin { get; set; }

        [DisplayName("ФИО администратора")]
        public string Fio_Admin { get; set; }

        [DisplayName("ID регистрационного журнала")]
        public int Id_Journal { get; set; }
    }
}
