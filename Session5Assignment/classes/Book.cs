using Session5Assignment.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5Assignment.classes
{
    public class Book
    {
        private string password = "secret";

        internal int copiesInStock = 5;

        public string title = "random name";

        public Genres genres=Genres.Science;
    }
}
