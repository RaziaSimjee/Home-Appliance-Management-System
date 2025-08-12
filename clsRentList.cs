using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRentalSystem
{
    class clsRentList
    {
        private string _RentID ,_CustomerID, _ApplianceID, _applianceName;
        private DateTime _rentStartDate, _rentEndDate;
        private int _quantity , _totalMonths;
        private double _price, _totalPrice;


        public String RentID
        {
            get
            {
                return _RentID;
            }
            set
            {
                _RentID = value;
            }
        }

        public String CustomerID
        {
            get
            {
                return _CustomerID;
            }
            set
            {
                _CustomerID = value;
            }
        }

        
        public string ApplianceID
        {
            get
            {
                return _ApplianceID;
            }
            set
            {
                _ApplianceID = value;
            }
        }

        public string ApplianceName
        {
            get
            {
                return _applianceName;
            }
            set
            {
                _applianceName = value;
            }
        }

        public DateTime RentStartDate
        {
            get
            {
                return _rentStartDate;
            }
            set
            {
                _rentStartDate = value;
            }
        }

        public DateTime RentEndDate
        {
            get
            {
                return _rentEndDate;
            }
            set
            {
                _rentEndDate = value;
            }
        }

        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                _quantity = value;
            }
        }

        public int TotalMonths
        {
            get
            {
                return _totalMonths;
            }
            set
            {
                _totalMonths = value;
            }
        }

        public double Price
        {
            get
            {
                return _price;
            }
            set
            {
                _price = value;
            }
        }

        public double TotalPrice
        {
            get
            {
                return _totalPrice;
            }
            set
            {
                _totalPrice = value;
            }
        }

        
    }
}

