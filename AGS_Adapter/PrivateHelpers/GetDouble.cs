/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BH.Engine.Base;
using BH.oM.Quantities.Attributes;

namespace BH.Adapter.AGS
{
    public static partial class Convert
    {
        /***************************************************/
        /**** Private Methods                           ****/
        /***************************************************/

        private static double GetDouble(Dictionary<string, string> data, Dictionary<string, string> units, string heading)
        {
            if (!data.ContainsKey(heading))
            {
                Compute.RecordWarning($"The heading {heading} was not found within the data.");
                return double.NaN;
            }

            string text = data[heading];

            double number;
            if(text.Contains("<"))
                text = text.Replace("<", "").Trim();

            if (!double.TryParse(text, out number))
                number = double.NaN;

            if (number != double.NaN)
                number = Convert.Units(number, units[heading]);

            return number;

        }

        /***************************************************/

    }
}







