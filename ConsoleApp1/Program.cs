
using FDSServer.Data;

using (var context = new AppDbContext())
{
    // Get the top 5 newest records ordered by DateTime descending
    var top5Data = context.FloodData
                          .OrderByDescending(f => f.DateTime)
                          .Take(5)
                          .ToList();

    // Store each record in separate variables
    var newestRecord = top5Data.ElementAtOrDefault(0);
    var secondNewestRecord = top5Data.ElementAtOrDefault(1);
    var thirdNewestRecord = top5Data.ElementAtOrDefault(2);
    var fourthNewestRecord = top5Data.ElementAtOrDefault(3);
    var fifthNewestRecord = top5Data.ElementAtOrDefault(4);

    // Example of how to access sensor data
    if (newestRecord != null)
    {
        var sensor1Value = newestRecord.Sensor1;
        var sensor2Value = newestRecord.Sensor2;
        var sensor3Value = newestRecord.Sensor3;
        // Do something with the sensor values
    }
}


Console.WriteLine("Hello, World!");
