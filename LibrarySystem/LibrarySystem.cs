using System;
using System.Collections.Generic;
using System.Linq;

// Task 1: LibraryItem class and ItemType enum
public enum ItemType
{
    Novels,
    Magazine,
    TextBook
}

public abstract class LibraryItem
{
    private readonly int _id;
    private readonly string _title;
    
    public int Id => _id;
    public string Title => _title;
    public ItemType Type { get; }
    
    public LibraryItem(int id, string title, ItemType type)
    {
        _id = id;
        _title = title;
        Type = type;
    }
    
    public abstract string GetDetails();
}

// Task 2: Novel class
public class Novel : LibraryItem
{
    private readonly string _author;
    
    public string Author => _author;
    
    public Novel(int id, string title, string author) 
        : base(id, title, ItemType.Novels)
    {
        _author = author;
    }
    
    public override string GetDetails()
    {
        return $"Novel: {Title} by {Author}";
    }
}

// Task 3: Magazine class
public class Magazine : LibraryItem
{
    private readonly int _issueNumber;
    
    public int IssueNumber => _issueNumber;
    
    public Magazine(int id, string title, int issueNumber) 
        : base(id, title, ItemType.Magazine)
    {
        _issueNumber = issueNumber;
    }
    
    public override string GetDetails()
    {
        return $"Magazine: {Title}, Issue #{IssueNumber}";
    }
}

// Task 4: TextBook class
public class TextBook : LibraryItem
{
    private readonly string _publisher;
    
    public string Publisher => _publisher;
    
    public TextBook(int id, string title, string publisher) 
        : base(id, title, ItemType.TextBook)
    {
        _publisher = publisher;
    }
    
    public override string GetDetails()
    {
        return $"TextBook: {Title}, Published by {Publisher}";
    }
}

// Task 5: Member class
public class Member
{
    private readonly string _name;
    private readonly List<LibraryItem> _borrowedItems = new List<LibraryItem>();
    
    public string Name => _name;
    
    public Member(string name)
    {
        _name = name;
    }
    
    public string BorrowItem(LibraryItem item)
    {
        if (_borrowedItems.Count >= 3)
        {
            return "You cannot borrow more than 3 items.";
        }
        
        _borrowedItems.Add(item);
        return $"{item.Title} has been added to {_name}'s borrowed items.";
    }
    
    public string ReturnItem(LibraryItem item)
    {
        if (_borrowedItems.Contains(item))
        {
            _borrowedItems.Remove(item);
            return $"{item.Title} has been successfully returned.";
        }
        
        return $"{item.Title} was not in {_name}'s borrowed items.";
    }
    
    public List<LibraryItem> GetBorrowedItems()
    {
        return _borrowedItems.ToList(); // Return a copy to prevent external modification
    }
}

// Task 6: LibraryManager class
public class LibraryManager
{
    private readonly List<LibraryItem> _catalog = new List<LibraryItem>();
    private readonly List<Member> _members = new List<Member>();
    
    public void AddItem(LibraryItem item)
    {
        _catalog.Add(item);
    }
    
    public void RegisterMember(Member member)
    {
        _members.Add(member);
    }
    
    public void ShowCatalog()
    {
        Console.WriteLine("\nLibrary Catalog:");
        Console.WriteLine("-----------------");
        foreach (var item in _catalog)
        {
            Console.WriteLine($"ID: {item.Id} - {item.GetDetails()}");
        }
        Console.WriteLine();
    }
    
    public LibraryItem? FindItemById(int id) => _catalog.Find(i => i.Id == id);
    
    public Member? FindMemberByName(string name) => _members.Find(m => m.Name == name);
}

// Task 7: Main Program
class Program
{
    static void Main(string[] args)
    {
        // Create library manager
        LibraryManager library = new LibraryManager();
        
        // Add items to the library
        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 125));
        library.AddItem(new TextBook(3, "Introduction to C#", "Microsoft Press"));
        library.AddItem(new Novel(4, "1984", "George Orwell"));
        library.AddItem(new Magazine(5, "Time", 2023));
        
        // Create members
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");
        
        // Register members
        library.RegisterMember(alice);
        library.RegisterMember(bob);
        
        // Show catalog
        library.ShowCatalog();
        
        // Alice borrows items with IDs 1, 2, and 3
        LibraryItem? item = library.FindItemById(1);
        if (item != null)
            Console.WriteLine(alice.BorrowItem(item));
        
        item = library.FindItemById(2);
        if (item != null)
            Console.WriteLine(alice.BorrowItem(item));
        
        item = library.FindItemById(3);
        if (item != null)
            Console.WriteLine(alice.BorrowItem(item));
        
        // Try to borrow a 4th item
        item = library.FindItemById(4);
        if (item != null)
            Console.WriteLine(alice.BorrowItem(item));
    }
}
