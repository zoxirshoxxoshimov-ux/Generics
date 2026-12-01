using System;
using GenericClass;

Console.WriteLine("======================");

ValueHolder<int> number = new ValueHolder<int>(25);
ValueHolder<string> language = new ValueHolder<string>("C#");
ValueHolder<decimal> price = new ValueHolder<decimal>(149.99m);

number.Show();
language.Show();
price.Show();

Console.WriteLine("======================");

NamedValue<int, string> laptop =
    new NamedValue<int, string>(101, "Laptop");

NamedValue<string, double> currency =
    new NamedValue<string, double>("Currency", 12450.50);

laptop.Describe();
currency.Describe();

Console.WriteLine("======================");

GenericQueue<string> names = new GenericQueue<string>();

names.Enqueue("Ali");
names.Enqueue("Vali");
names.Enqueue("Hasan");

Console.WriteLine("Queue count: " + names.Count);
Console.WriteLine("First item: " + names.Peek());
Console.WriteLine("Removed item: " + names.Dequeue());
Console.WriteLine("New first item: " + names.Peek());
Console.WriteLine("Queue count: " + names.Count);

GenericQueue<int> numbers = new GenericQueue<int>();

numbers.Enqueue(10);
numbers.Enqueue(20);
numbers.Enqueue(30);

Console.WriteLine("First number: " + numbers.Peek());
Console.WriteLine("Removed number: " + numbers.Dequeue());
Console.WriteLine("Numbers count: " + numbers.Count);

Console.WriteLine("======================");

IEntityRepository<Book> repository =
    new InMemoryEntityRepository<Book>();

Book book1 = new Book(1, "Clean Code");
Book book2 = new Book(2, "C# in Depth");

repository.Add(book1);
repository.Add(book2);

Book? foundBook = repository.FindById(2);

if (foundBook != null)
{
    Console.WriteLine("Found book: " + foundBook.Title);
}

Console.WriteLine("Total books: " + repository.GetAll().Count);

bool removedExisting = repository.Remove(1);
bool removedMissing = repository.Remove(100);

Console.WriteLine("Removed existing book: " + removedExisting);
Console.WriteLine("Removed missing book: " + removedMissing);
Console.WriteLine("Books remaining: " + repository.GetAll().Count);


