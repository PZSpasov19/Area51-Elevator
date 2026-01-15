using Elevator_for_Base__Area_51____Exam_project;
using System.Diagnostics;

namespace Area51Elevator;

public class Program
{
    static void Main(string[] args)
    {
        Elevator elevator = new Elevator();
        Agent agentSystem = new Agent(elevator);


        //Starting the agent system
        for (int i = 0; i < agentSystem.Agents.Length; i++)
        {
            Thread run = new Thread(agentSystem.Run);
            run.Start(i);
        }
    }
}