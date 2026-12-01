using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP1PR2
{
    public class Appointment
    {
        public Client Client { get; set; }
        public Trainer Trainer { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }

        public override string ToString()
        {
            return $"{Trainer.LastName} {Trainer.FirstName} {Trainer.MiddleName} | " + $"{Trainer.Specialty} | {Date.ToShortDateString()} {Time}";
        }
    }
}
