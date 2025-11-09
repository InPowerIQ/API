/*------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                             07-Feb-2025                       Initial
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
namespace DAL_NExTTPic.Helpers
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
