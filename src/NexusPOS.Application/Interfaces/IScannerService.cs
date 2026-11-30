using System;

namespace NexusPOS.Application.Interfaces
{
    public interface IScannerService
    {
        event EventHandler<string> BarcodeScanned;
        void StartListening();
        void StopListening();
    }
}
