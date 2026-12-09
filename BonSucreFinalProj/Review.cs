using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class Review
    {
        /// <summary>
        /// Identifier for the Review
        /// </summary>
        public int ReviewID { get; set; }
        /// <summary>
        /// Identifier for the matching customer
        /// </summary>
        public int CustomerID { get; set; }
        /// <summary>
        /// Identifier for the matching dessert
        /// </summary>
        public int DessertID { get; set; } 
        /// <summary>
        /// The score 1 through 5 for each dessert
        /// </summary>
        public int Score { get; set; }
    }
}
