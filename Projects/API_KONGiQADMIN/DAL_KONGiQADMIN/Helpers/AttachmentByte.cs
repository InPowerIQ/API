/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D	                            18-Feb-2025              		   Initial
          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

namespace DAL_KONGiQADMIN.Helpers
{
    public class AttachmentByte
    {
        public byte[] BufferedStream(Stream stream)
        {
            byte[] bytes;
            using (var bufferedStream = new BufferedStream(stream))
            {
                using var memoryStream = new MemoryStream();
                bufferedStream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }
            return bytes;
        }
    }
}
