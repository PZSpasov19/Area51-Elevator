using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Elevator_for_Base__Area_51____Exam_project
{
    internal class Elevator
    {
        //The floors are stored in an array
        private string[] floors = { "G", "S", "TS1", "TS2" };

        //Access by security level
        public int[][] AccessTable =
        {
            new int[] {0}, //Secutiry level: Confidential
            new int[] {0, 1}, //Secutiry level: Secret
            new int[] {0, 1, 2, 3} //Secutiry level: Top Secret
        };

        private int currentFloor = 0;
        private bool busy = false;

        private readonly object locker = new object();

        //Moving the elevator
        public void MoveTo(int target)
        {
            while(currentFloor != target)
            {
                Thread.Sleep(1000);
                if(currentFloor < target)
                {
                    currentFloor++;
                }
                else
                {
                    currentFloor--;
                }

                Console.WriteLine($"The elevator is at {floors[currentFloor]}");
            }
        }

        //Checking for security level
        private bool HasAccess(int securityLevel, int floor)
        {
            foreach(int allowed in AccessTable[securityLevel])
            {
                if(allowed == floor)
                {
                    return true;
                }
            }
            return false;
        }

        public void UseElevator(int agentIndex, int securityLevel, int agentFloor)
        {
            lock (locker)
            {
                while (busy)
                {
                    Monitor.Wait(locker);
                }

                busy = true;
                Console.WriteLine($"Agent {agentIndex} called the elevator");
                //Move the elevator to the agent
                MoveTo(agentFloor);

                //Choose a random destination
                Random randomDestination = new Random();
                int destination;
                do
                {
                    destination = randomDestination.Next(0, floors.Length);
                }while(destination == agentFloor);

                Console.WriteLine($"Agent {agentIndex} wants to go to {floors[destination]} floor");


                MoveTo(destination);
                int newFloor = agentFloor;

                //Check if the agent has access to the floor by his security level
                if (HasAccess(securityLevel, destination))
                {
                    Console.WriteLine($"Door opened at {floors[destination]}");
                    newFloor = destination;
                    Console.WriteLine($"Agent {agentIndex} is at {floors[destination]} floor");
                }
                else
                {
                    Console.WriteLine($"ACCESS DENIED!!! YOU DON'T HAVE THE REQUERED SECURITY LEVEL TO ENTER {floors[destination]}");
                }
                Console.WriteLine();
                busy = false;
                Monitor.PulseAll(locker);

            }
        }

    }
}
