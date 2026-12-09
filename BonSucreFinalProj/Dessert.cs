using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class Dessert
    {
        /// <summary>
        /// Identifier for the dessert
        /// </summary>
        public int DessertID { get; set; }
        /// <summary>
        /// Name of the dessert
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// Price in double format of the dessert
        /// </summary>
        public double Price { get; set; }
        /// <summary>
        /// Category of the dessert
        /// </summary>
        public string? Category { get; set; }
    }
}
