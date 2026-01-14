//ST10030798
//Sven Masche
//CLDV6212 Part 2 B
using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Blobs;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Reflection.Metadata;

namespace st10030798_CLDV6212_POE_Part2_B
{
    public class Function1
    {
        [FunctionName("Function1")]
        public async Task RunAsync([QueueTrigger("st10030798-cldv6212-poe", Connection = "connectionString")] string myQueueItem, ILogger log)
        {
            log.LogInformation($"C# Queue trigger function processed: {myQueueItem}"); //logging
                                                                                   
            //azure blob info
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=10030798;AccountKey=Ybmdj7P5BiikhIc1mAkE6h9QYGVPeTV5OKVllaU5Sw1Q77Ukf/ya1J0tLCRBR/0VGPMu8O1OLKbE+AStdPG5JQ==;EndpointSuffix=core.windows.net";
            string containerName = "data-container-poe-cldv6212";
            string blobName = "Vaccination_Info.txt";

            // creating the blob client
            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Use AppendBlobClient for an append blob
            AppendBlobClient appendBlobClient = containerClient.GetAppendBlobClient(blobName);

            //if blob does not exist
            if (!await appendBlobClient.ExistsAsync())
            {
                await appendBlobClient.CreateAsync(); //create it
            }

            // append the string with a newline character
            string contentWithNewLine = myQueueItem + "\n";

            // convrt the string to a stream
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(contentWithNewLine)))
            {
                // append the stream to the append blob
                await appendBlobClient.AppendBlockAsync(stream);
            }
          
        }
        //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    }
}
//=======================================================================================================================================================================================

