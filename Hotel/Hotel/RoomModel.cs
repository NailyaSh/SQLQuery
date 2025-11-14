using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    public class RoomModel
    {
        [DisplayName("№ комнаты")]
        public int Num_Room { get; set; }

        [DisplayName("Тип")]
        public string Type { get; set; }

        [DisplayName("Кол-во спальных мест")]
        public int Bed { get; set; }

        [DisplayName("Стоимость")]
        public int Cost { get; set; }

        [DisplayName("Состояние")]
        public string Condition { get; set; }

        [DisplayName("ID ключ-карты")]
        public int Id_Key { get; set; }

    }
}
