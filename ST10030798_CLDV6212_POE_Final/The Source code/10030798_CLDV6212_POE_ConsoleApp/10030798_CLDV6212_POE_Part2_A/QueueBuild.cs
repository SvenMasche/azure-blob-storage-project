//ST10030798
//Sven Masche
//CLDV6212 Part 2 A
using Azure.Storage.Queues;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10030798_CLDV6212_POE_Part2_A
{
    class QueueBuild //this class is responsible for building the queue message and sending it to the queue
    {
        public async Task Build(string input) //this method sends message to the queue
        {
            string message = input; //setting the message variable as the input

            //converting my input to a base64 encoding so that my function doesnt explode
            byte[] bytes = Encoding.UTF8.GetBytes(message);
            string base64String = Convert.ToBase64String(bytes);

            string connectionString = "DefaultEndpointsProtocol=https;AccountName=10030798;AccountKey=Ybmdj7" +
                "P5BiikhIc1mAkE6h9QYGVPeTV5OKVllaU5Sw1Q77Ukf/ya1J0tLCRBR/0VGPMu8O1OLKbE+AStdPG5JQ==;EndpointSuffix=core.windows.net";

            string queueName = "st10030798-cldv6212-poe"; //name of the queue

            QueueServiceClient queueServiceClient = new QueueServiceClient(connectionString); //initialising with connection string

            QueueClient queueClient = queueServiceClient.GetQueueClient(queueName);  //initialising with queue name

            await queueClient.SendMessageAsync(base64String); //sending the encoded message to quue
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    }
}
//==================================================================================| (• ◡•)| (❍ᴥ❍ʋ)====================================================================================
