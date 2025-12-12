namespace HotelListing.Api.Constants
{


    //Bu class'daki þemalarý farklý tipteki Authentication yapýlarýný kullanabilmek için standart ad görevi ile
    //oluþturuyoruz. Örn BasicAuth kullanacak bir endpointe ait
    //[Authorize(AuthenticationSchemes = AuthenticationDefaults.BasicScheme)] attribute'ýnda
    //hangi BasicAuth yapýsýný kullanacaðýný belirtmemize yarýyor.

    public class AuthenticationDefaults
    {
        public const string BasicScheme = "Basic"; //basic auth için de gerekiyor. Basic Auth þemasý için isim

        public const string AppName = "HotelListinApi";//basic auth için de gerekiyor.
                                                       //Basic Auth realm veya uygulama kimliði

        public const string ApiKeyScheme = "ApiKey"; //Api key validations için gerekli.
                                                     //API Key authentication þemasý için isim

        public const string ApiKeyHeaderName = "X-Api-Key";//Api key validations için gerekli. 
                                                           //API key’in header’da gönderileceði alan
    }
}
