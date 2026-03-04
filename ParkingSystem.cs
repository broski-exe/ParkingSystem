using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ParkingSystem
{
    public class ParkingSystem
    {
        private int big;
        private int medium;
        private int small;


        public ParkingSystem(int big, int medium, int small)
        {
            this.big = big;
            this.medium = medium;
            this.small = small;

        }

        public bool addCar(int carType)
        {
            switch (carType)
            {
                case 1:
                    if (this.big == 0)
                    {
                        return false;
                    }
                    this.big--;
                    return true;
                case 2:
                    if (this.medium == 0)
                    {
                        return false;
                    }
                    this.medium--;
                    return true;

                case 3:
                    if (this.small == 0)
                    {
                        return false;
                    }
                    this.small--;
                    return true;

            }

            return false;
        }
    }
}
            

