#region Klasik Reflection
//var firstNameProperty = typeof(Person)
//.GetProperty(nameof(Person.FirstName));
#endregion
#region UnsafeAccessorAttribute
using System.Runtime.CompilerServices;

//Person person = new() { FirstName = "Gençay", LastName = "YILDIZ" };

#region Eski Yol
//person.GetType()
//    .GetField("_fullName")!
//    .SetValue(person, "Gençay YILDIZ");
#endregion
#region Yeni Yol
#region Varyasyon 1
//[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_fullName")]
//static extern ref string SetPersonFullName(Person person);

//SetPersonFullName(person) = "Gençay YILDIZ"; 
#endregion
#region Varyasyon 2
//[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_fullName")]
//static extern ref string SetPersonFullName(Person person);

//ref string fullName = ref SetPersonFullName(person);
//fullName = "Gençay YILDIZ";
#endregion
#endregion

#region Metotlarda Kullanım
//[UnsafeAccessor(UnsafeAccessorKind.Method, Name = nameof(Person.GetFullName))]
//static extern string GetPersonFullName(Person person);

//var fullName = GetPersonFullName(person);

//Console.WriteLine(fullName);
#endregion
#region Constructor'da Kullanımı
//[UnsafeAccessor(UnsafeAccessorKind.Constructor)]
//static extern Person PersonInitialize(string fullName);
//Person person = PersonInitialize("Gençay YILDIZ");
#endregion

#endregion

public class Person
{
    public Person() { }
    public Person(string fullName)
        => _fullName = fullName;

    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string _fullName;

    public string GetFullName()
        => $"{FirstName} {LastName}".Trim();

    public void Rename(string first, string? middle, string last)
    {
        FirstName = first ?? string.Empty;
        MiddleName = middle ?? string.Empty;
        LastName = last ?? string.Empty;
    }
}
