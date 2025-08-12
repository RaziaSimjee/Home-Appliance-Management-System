using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRentalSystem
{
    class clsApplianceCatalog
    {
        private string _ApplianceID, _ApplianceName, _Category, _Brand, _Model, _Dimension, _Color, _Notes , _adminID;
        private double _EnergyConsumption, _MonthlyFees;
        private int _Quantity;

        public String ApplianceID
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

        public String ApplianceName
        {
            get
            {
                return _ApplianceName;
            }
            set
            {
                _ApplianceName = value;
            }
        }

        public String Category
        {
            get
            {
                return _Category;
            }
            set
            {
                _Category = value;
            }
        }

        public String Brand
        {
            get
            {
                return _Brand;
            }
            set
            {
                _Brand = value;
            }
        }

        public String Model
        {
            get
            {
                return _Model;
            }
            set
            {
                _Model = value;
            }
        }

        public String Dimension
        {
            get
            {
                return _Dimension;
            }
            set
            {
                _Dimension = value;
            }
        }

        public string Color
        {
            get
            {
                return _Color;
            }
            set
            {
                _Color = value;
            }
        }

        public string Notes
        {
            get
            {
                return _Notes;
            }
            set
            {
                _Notes = value;
            }
        }

        public double EnergyConsumption
        {
            get
            {
                return _EnergyConsumption;
            }
            set
            {
                _EnergyConsumption = value;
            }
        }

        public double MonthlyFees
        {
            get
            {
                return _MonthlyFees;
            }
            set
            {
                _MonthlyFees = value;
            }
        }

        public int Quantity
        {
            get
            {
                return _Quantity;
            }
            set
            {
                _Quantity = value;
            }
        }

        public string AdminID
        {
            get
            {
                return _adminID;
            }
            set
            {
                _adminID = value;
            }
        }


    }
}
