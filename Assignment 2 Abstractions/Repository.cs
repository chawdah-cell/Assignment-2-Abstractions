// Generic Repository class
// T represents any class type
// where T : BaseEntity means:
// T must inherit from BaseEntity

public class Repository<T> where T : BaseEntity
{
    // Add method
    // Takes an object of type T
    // Returns the string "Add"
    public string Add(T entity)
    {
        return "Add";
    }

    // Update method
    // Takes an object of type T
    // Returns the string "Update"
    public string Update(T entity)
    {
        return "Update";
    }

    // Delete method
    // Takes an object of type T
    // Returns the string "Delete"
    public string Delete(T entity)
    {
        return "Delete";
    }

    // GetAll method
    // Returns the string "GetAll"
    public string GetAll()
    {
        return "GetAll";
    }
}