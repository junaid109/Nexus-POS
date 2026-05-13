using NexusPOS.Application.Interfaces;
using System;

namespace NexusPOS.Infrastructure.Services
{
    public class MockScannerService : IScannerService
    {
        public event EventHandler<string>? BarcodeScanned;

        public void Start()
        {
            // Hardware scanner listeners start here in production.
        }

        public void Stop()
        {
        }

        public void SimulateScan(string barcode)
        {
            BarcodeScanned?.Invoke(this, barcode);
        }
    }
}
