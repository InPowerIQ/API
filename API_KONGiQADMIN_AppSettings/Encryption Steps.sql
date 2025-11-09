Nishanthi Devaraj API:
-------

ADD – AppSettings.json:
------------------------------------
      "Env": "API_KONGIQ_ADMIN_PROD"


In Project
--------------
1. Open Corresponding API Project.
2. Open Program.cs file
3. Paste the below code and Encrypt the following values

var keyy = AESEncrypt.GenerateRandomKey(); // to create key

AESEncrypt aESTest = new AESEncrypt(keyy + "|" + Convert.ToBase64String(new byte[16]), "Program.cs");
var adsConn = aESTest.EncToBase64("");
var TNSName = aESTest.EncToBase64("");
var TNSDescriptor = aESTest.EncToBase64("");
var JWTKey = aESTest.EncToBase64("");
var TFADeviceTrustTokenEncryptKey = aESTest.EncToBase64("");
var PWDPvtKey = aESTest.EncToBase64("");
var PIIEncPvtKey = aESTest.EncToBase64("");


4. Set Environment variable in the Server.

                API_KONGIQ_ADMIN_PROD : value of keyy --> For sample "Idgjkdjglk4WJ5iafzgVJI4ba9hhgeMk98djklsgjg="  // Created Key in the previous step

5. Get the values from the above variables which are needed to place/store in Appsettings
