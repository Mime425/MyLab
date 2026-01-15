using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstlab1
{
    internal class car
    {
    }

    public class Car
    {
        private int year;
        public string model;
        private string brand;

        public Car()
        {
            year = 0;
            model = "";
            brand = "";
        }

        public void setYear(int newYear)
        {
            this.year = newYear;
        }

        public int getYear()
        {
            return this.year;
        }

        public void setModel(string newModel)
        {
            this.model = newModel;
        }

        public string getModel()
        {
            return this.model;
        }

        public void setBrand(string newBrand)
        {
            this.brand = newBrand;
        }

        public string getBrand()
        {
            return this.brand; //the purpose of this function 
        }
    }
}


/*
public Car(int year, string Model, string brand)
{
this.year = year;
this.Model = Model;
this.brand = brand;
}

Car setter to update information 

public doesnt need the getter, if its private we need setters

Car C3 = new Car(2020, "BMW", "XS");  X  wrong
Car C4 =  new Car("BMW", 2020, "X5"); X wrong, error 


