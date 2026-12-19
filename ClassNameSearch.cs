using Lab3Tony.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3Tony
{
    
    public class ClassNameSearch
    {
        public static int? GetId(
            Lab2Version2DBContext context,
            string ClassName)
        {
            var Class = context.Classes
                .FirstOrDefault(k => k.ClassName == ClassName.Trim());

            if (Class == null)
            {
                return null; //finns inte
            }
            return Class.Id;
            }
        }
    }

