using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Elevator_for_Base__Area_51____Exam_project
{
    internal class Agent
    {
        //Agents stored in an array
        public string[] Agents = { "Confidential", "Secret", "TopSecret" };

        //The security levels
        private int[] secutiryLevels = { 0, 1, 2 };

        //Each agent has a current floor
        public int[] currentFloor = { 0, 0, 0 };

        private Elevator elevator;

        public Agent(Elevator elevator)
        {
            this.elevator = elevator;
        }

        //Thread worker for every agent
        public void Run(object obj)
        {
            int index = (int)obj;
            Random rnd = new Random();

            Console.WriteLine($"{Agents[index]} agent has entered the base");

            for(int i = 0; i <= 1; i++)
            {
                Thread.Sleep(rnd.Next(1000, 3000));

                elevator.UseElevator(
                    index,
                    secutiryLevels[index],
                    currentFloor[index]
                    );
            }
            Console.WriteLine($"{Agents[index]} agent has left the base");
            Console.WriteLine();
        }
    }
}
