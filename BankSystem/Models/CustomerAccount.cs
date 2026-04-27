using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    public class CustomerAccount
    {

        public int CustomerId { get; set; }
        public int AccountNumber { get; set; }
        public DateTime OwnerShipStartDate { get; set; }
        public string OwnerShipType { get; set; }
        public string AccountStatus { get; set; }


        public Customer Customer { get; set; }
        public Account Account { get; set; }

    }
}
