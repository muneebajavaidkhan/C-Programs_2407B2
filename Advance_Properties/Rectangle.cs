using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advance_Properties
{
    internal class Rectangle:Figure
    {
        float dimensionOne;
        float dimensionTwo;

        public override float DimensionOne { set { 
            if(value <= 0)
                {
                    dimensionOne = 0;
                }
                else
                {
                    dimensionOne = value;
                }
            } }
        public override float DimensionTwo { 
            set {

                if (value <= 0) {
                    dimensionTwo = 0;
                }
                else
                {
                    dimensionTwo = value;
                }
            } 
        }
        public float Area()
        {
            return dimensionOne * dimensionTwo;
        }
    }
   
}
