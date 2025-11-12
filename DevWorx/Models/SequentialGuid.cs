namespace DevWorx.Models
{
    public class SequentialGuid
    {
        public static Guid NewSequentialGuid()
        {
            var randomGuid = Guid.NewGuid();
            var randomBytes = randomGuid.ToByteArray();

            var timestamp = BitConverter.GetBytes(DateTime.UtcNow.Ticks);

            // Replace the last 6 bytes with timestamp (for sequential ordering)
            randomBytes[10] = timestamp[1];
            randomBytes[11] = timestamp[0];
            randomBytes[12] = timestamp[3];
            randomBytes[13] = timestamp[2];
            randomBytes[14] = timestamp[5];
            randomBytes[15] = timestamp[4];

            return new Guid(randomBytes);
        }
    }
}
