using NexusPOS.Application.Interfaces;
using System;

namespace NexusPOS.Infrastructure.Services
{
    public class MockScannerService : IScannerService
    {
        public event EventHandler<string>? BarcodeScanned;

        public void StartListening()
        {
            // Hardware scanner listeners start here in production.
        }

        public void StopListening()
        {
        }

        public void SimulateScan(string barcode)
        {
            BarcodeScanned?.Invoke(this, barcode);
        }
    }
}
