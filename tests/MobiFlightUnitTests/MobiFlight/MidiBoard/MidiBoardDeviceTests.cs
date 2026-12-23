namespace MobiFlight
{
    [TestClass()]
    public class MidiBoardDeviceTests
    {
        [TestMethod()]
        public void MidiBoardOutputDevice_HasCorrectType()
        {
            // Arrange

            // Act
            var outputDevice = new MidiBoardOutputDevice();
            
            // Assert
            Assert.AreEqual(DeviceType.Output, outputDevice.Type);
            Assert.IsFalse(outputDevice.UseRawValue);
        }

        [TestMethod()]
        public void ResolveMidiOutputValue_ShouldUseValueOnAndValueOff_WhenBinaryMode()
        {
            var dev = new MidiBoardOutputDevice
            {
                ValueOn = 27,
                ValueOff = 0,
                UseRawValue = false
            };

            dev.State = 0;
            Assert.AreEqual((byte)0, MidiBoard.ResolveMidiOutputValue(dev));

            dev.State = 1;
            Assert.AreEqual((byte)27, MidiBoard.ResolveMidiOutputValue(dev));

            dev.State = 7;
            Assert.AreEqual((byte)27, MidiBoard.ResolveMidiOutputValue(dev));
        }

        [TestMethod()]
        public void ResolveMidiOutputValue_ShouldSendClampedRawState_WhenUseRawValueEnabled()
        {
            var dev = new MidiBoardOutputDevice
            {
                ValueOn = 27,
                ValueOff = 0,
                UseRawValue = true
            };

            dev.State = 0;
            Assert.AreEqual((byte)0, MidiBoard.ResolveMidiOutputValue(dev));

            dev.State = 7;
            Assert.AreEqual((byte)7, MidiBoard.ResolveMidiOutputValue(dev));

            dev.State = 13;
            Assert.AreEqual((byte)13, MidiBoard.ResolveMidiOutputValue(dev));

            dev.State = 200;
            Assert.AreEqual((byte)127, MidiBoard.ResolveMidiOutputValue(dev));
        }
    }
}
