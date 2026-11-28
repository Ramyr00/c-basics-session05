// See https://aka.ms/new-console-template for more information

using Session5Assignment.classes;
using Session5Assignment.Enums;

#region Question 1
Book book = new Book();

//Console.WriteLine(book.password);
//we can't print it because it's a private so it can't be accesessed from outside of the class


#endregion

#region Question 2

Console.WriteLine(book.copiesInStock);

//yes it compiles because it's set as internal so it can be accessed anywhere within the same project



#endregion

#region Question 3

book.title = "another random name";
Console.WriteLine(book.title);

#endregion

#region Question 4

Console.WriteLine(book.genres);

#endregion

#region Question 5

Console.WriteLine((int)Genres.Science);
Console.WriteLine((int)Genres.NonFiction);
Console.WriteLine((int)Genres.Fiction);

#endregion

#region Question 6

int genreNumber = 1;
Console.WriteLine((Genres)genreNumber);


#endregion

#region Question 7

Genres genres = Genres.Fiction;
Console.WriteLine(genres.ToString());


#endregion

#region Question 8

string genreText = "Science";
Genres genres2 = Enum.Parse<Genres>( genreText);
Console.WriteLine(genres2);
#endregion

#region Question 9

string genreText2= "Mystery";

Console.WriteLine(Enum.TryParse<Genres>(genreText2, true, out Genres result)
    ? result.ToString() : "unkown Genre"
    );

#endregion