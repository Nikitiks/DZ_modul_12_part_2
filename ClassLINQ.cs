using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_modul_12_part_2
{
    class ComparerDevice : IEqualityComparer<Device>
    {
        public bool Equals(Device? x, Device? y)
        {
            if (x == null || y == null) return false;

            return x.Name == y.Name && x.Manufacturer == y.Manufacturer && x.Price == y.Price;
        }

        public int GetHashCode(Device obj)
        {
            return HashCode.Combine(obj.Name, obj.Manufacturer, obj.Price);
        }
    }
    class Device : IComparable<Device>
    {
        public string Name { get; set; }               
        public string Manufacturer { get; set; }        
        public decimal Price { get; set; }              

        public Device(string name, string manufacturer, decimal price)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
        }

        public override string ToString()
        {
            return $"Название: {Name}\nПроизводитель: {Manufacturer}\nСтоимость: {Price} грн";
        }

        public bool Equals(Device? x, Device? y)
        {
            return x.Name == y.Name && x.Manufacturer == y.Manufacturer && x.Price == y.Price;
        }

        public int GetHashCode([DisallowNull] Device obj)
        {
            return HashCode.Combine(obj.Name,obj.Manufacturer,obj.Price);
        }


        public int CompareTo(Device? other)
        {
            return Equals(other) ? 1 : 0;
        }
    }
    public class Phone
    {
        public string ModelName { get; set; }         
        public string Manufacturer { get; set; }      
        public decimal Price { get; set; }           
        public DateTime ReleaseDate { get; set; }     

        
        public Phone() { }

        
        public Phone(string modelName, string manufacturer, decimal price, DateTime releaseDate)
        {
            ModelName = modelName;
            Manufacturer = manufacturer;
            Price = price;
            ReleaseDate = releaseDate;
        }

        
        public override string ToString()
        {
            return $"Телефон: {ModelName}\n" +
                   $"Производитель: {Manufacturer}\n" +
                   $"Цена: {Price:C}\n" +
                   $"Дата выпуска: {ReleaseDate.ToShortDateString()}";
        }
    }
}
