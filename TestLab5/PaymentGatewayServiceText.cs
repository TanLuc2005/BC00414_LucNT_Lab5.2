using System;

namespace TestLab5
{

    public class PaymentGatewayServiceText
    {
        public string Pay(decimal amount, string account)
        {
            if (amount <= 0)
                return "Payment failed: Amount must be positive.";
            if (string.IsNullOrWhiteSpace(account))
                return "Payment failed: Account must be provided.";

            // Simulate payment logic
            return $"Payment of {amount:C} to account '{account}' succeeded.";
        }

        public bool ProcessPayment(string accountNumber, decimal amount)
        {
            if (amount <= 0) return false;
            if (string.IsNullOrWhiteSpace(accountNumber)) return false;
            return true;
        }
    }

    public class PaymentGatewayText
    {
        private readonly PaymentGatewayServiceText _service;

        public PaymentGatewayText()
        {
            _service = new PaymentGatewayServiceText();
        }

        public string ProcessPaymentText(decimal amount, string account)
        {
            return _service.Pay(amount, account);
        }

        public bool ProcessPayment(string accountNumber, decimal amount)
        {
            return _service.ProcessPayment(accountNumber, amount);
        }
    }
}
