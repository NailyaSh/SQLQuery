using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel
{
    class RoomerModel
    {
        [DisplayName("ID постояльца")]
        public int Id_Roomer { get; set; }

        [DisplayName("Фамилия")]
        public string Surname{ get; set; }

        [DisplayName("Имя")]
        public string Name { get; set; }

        [DisplayName("Отчество")]
        public string Patronymic { get; set; }

        [DisplayName("Паспорт")]
        public string Passport { get; set; }

        [DisplayName("Номер телефона")]
        public string Phone { get; set; }
    }
}
