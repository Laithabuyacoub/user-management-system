namespace user_management_system.models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using user_management_system.models.Repository;

public record UserRepository : repositoy<User>
{
    public AppDBContext _db { get; }
    public UserRepository(AppDBContext db) { _db = db; }

    public void Add(User entity)
    {
        _db.Users.Add(entity);
        _db.SaveChanges();
    }

    public void Delete(int id, User entity)
    {
        var data = Find(id);
        _db.Users.Remove(data);
        _db.SaveChanges();
    }

    public User? Find(int id)
    {
        return _db.Users.SingleOrDefault(a=>a.ID==id);
    }

    public void Update(int id, User entity)
    {
        _db.Users.Update(entity);
        _db.SaveChanges();
    }

    public IList<User> view()
    {
        return _db.Users.ToList();
    }

    User repositoy<User>.Find(int id)
    {
        throw new NotImplementedException();
    }
}