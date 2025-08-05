using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreads
{
    /*
     * Name: It is a predefined member property of a thread class.
     * using this property we can assign the user defined name to 
     * given thread as well as we can retrive the user defiend name 
     * of the given thread.
     * 
     * CurrentThread:
     * It is a predefined static member property of thread class
     * 
     * Current Thread property is represnting the instance of the 
     * current executing thread.
     * Current Thread property will retunr the current executing thrad object
     *  Example to assign a userdefined name to threads
     *  as well as retriving the current thread name
     */
    class myclass
    {
        internal void Method()
        {
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name + " = " + i);
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj=new myclass();
            ThreadStart tstart=new ThreadStart(obj.Method);
            Thread thr1 = new Thread(tstart);

            thr1.Start();
            thr1.Name = "ABC";
            Thread thr2 = new Thread(tstart);
            thr2.Start();
            thr2.Name = "XYZ";
            
        }
    }
}
