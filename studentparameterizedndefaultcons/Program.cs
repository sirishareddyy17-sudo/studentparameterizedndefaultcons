using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentparameterizedndefaultcons
{
    class Student
    {
        int Sid;
        string Sname;
        double Sfee;

        //when parameterized constructor created then default constructor not comes default in system..
        //.we have to manually create default constructor

        public Student()//deafault constructor
        {
            Sid = 1;
            Sname = "siri";
            Sfee = 100000;
        }


        public Student(int sid, string sname, int sfee)//parameterized constructor
        {
            Sid = sid;
            Sname = sname;
            Sfee = sfee;
        }
        public void Displaystudent()//display method
        {
            Console.WriteLine("student id is:" + Sid);
            Console.WriteLine("student name is:" +Sname);
            Console.WriteLine("student fee is:" +Sfee);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();//object creation
            s.Displaystudent();//default constructor values displayed
            Student stu=new Student(2,"anu",20000);//parameterized constructor values to be dispalayed
            stu.Displaystudent();

        }
    }
}
