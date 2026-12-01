using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP1PR2
{
    public class Client
    {
        public string LastName { get; set; }      // Фамилия
        public string FirstName { get; set; }     // Имя
        public string MiddleName { get; set; }    // Отчество
        public string Gender { get; set; }        // Пол
        public DateTime BirthDate { get; set; }   // Дата рождения
        public string Address { get; set; }       // Адрес
        public string Phone { get; set; }         // Телефон
        public string MembershipNumber { get; set; } // Абонемент

        public override string ToString()
        {
            return $"{LastName} {FirstName} {MiddleName}";
        }
    }
}
