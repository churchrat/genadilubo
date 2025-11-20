using ProektNomer2.Display;
using ProektNomer2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DisplayType = ProektNomer2.Display.Display;

namespace ProektNomer2.Controller
{
    public class Controller
    {
        private DisplayType display;
        private Model.Model model;

        public Controller()
        {
            display = new DisplayType();
            model = new Model.Model();
        }

        public void Run()
        {
            model.ExamHour = display.Print("Vuvedi chas na izpita ");
            model.ExamMinute = display.Print("Vuvedi minuti na izpita ");
            model.ArrivalHour = display.Print("Vuvedi chas na pristigane ");
            model.ArrivalMinute = display.Print("Vuvedi minuti na pristigane ");

            string result = model.CalculateStatus();
            string diff = model.Cal();

            display.Show(result);
            if (!string.IsNullOrEmpty(diff))
            {
                display.Show(diff);
            }
        }
    }
}