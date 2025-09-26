using Microsoft.Extensions.Configuration;

namespace ReqnrolProjectSeptemberBatch2025.Config
{
    public class GetDataFromJson
    {
        //Add dependencies
        //----- Microsoft.Extension.Configuration
        //----- Microsoft.Extension.Configuration.Binder
        //----- Microsoft.Extension.Configuration.FileExtension
        //----- Microsoft.Extension.Configuration.Json
        public IConfigurationRoot _config;

        //Initialize my object in a constructor
        public GetDataFromJson()
        {
            var builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("env.json");

            _config = builder.Build();
        }

        //Create a method to read the specific data i want
        public string GetSauceLabUrl => _config["env:sauce"]!;
    }
}
