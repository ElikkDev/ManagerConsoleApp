using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ManagerConsoleApp
{
    public class Manager <T> where T : BaseEntity
    {
        public List<T> items = new List<T>();

        public void Add(T entity)
        {
            foreach(var item in items)
            {
                if(item.Id == entity.Id)
                {
                    Console.WriteLine($" Object with id:{entity.Id} already in this list");
                    return;
                }
            }
            items.Add(entity);
            Console.WriteLine($"Object with id:{entity.Id}");
        }

        public void Remove(int id)
        {
            for(int i = 0; i < items.Count; i++)
            {
                if (items[i].Id == id)
                {
                    items.RemoveAt(i);
                    Console.WriteLine($" Object with id:{id} already removed this list");
                    return;
                }
            }

            Console.WriteLine($"Object with id: {id} has not found");
        }

        public void Update(T entity)
        {
            for(int i = 0; i < items.Count; i++)
            {
                if (items[i].Id == entity.Id)
                {
                    items[i] = entity;
                    Console.WriteLine($"Object with id{entity.Id} is updated");
                    return;
                }
            }

            Console.WriteLine($"{entity.Id} wasnt found");
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T GetById(int id)
        {
            foreach(var item in items)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }
            Console.WriteLine($"Object with id {id} isnt found");
            return null;
        }

    }
}
