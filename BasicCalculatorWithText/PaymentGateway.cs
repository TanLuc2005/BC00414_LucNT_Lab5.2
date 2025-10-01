using System;

namespace Lab5
{
    /// <summary>
    /// Provides payment processing logic.
    /// </summary>
    internal class PaymentService
    {
        /// <summary>
        /// Simulates payment processing.
        /// </summary>
        /// <param name="amount">Amount to pay.</param>
        /// <param name="account">Account identifier.</param>
        /// <returns>True if payment succeeded, false otherwise.</returns>
        public bool Pay(decimal amount, string account)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.", nameof(amount));
            if (string.IsNullOrWhiteSpace(account))
                throw new ArgumentException("Account must be provided.", nameof(account));

            // Simulate payment logic (always succeeds for demo)
            return true;
        }
    }

    /// <summary>
    /// Represents a simple payment gateway that uses PaymentService.
    /// </summary>
    internal class PaymentGateway
    {
        private readonly PaymentService _paymentService;

        public PaymentGateway()
        {
            _paymentService = new PaymentService();
        }

        /// <summary>
        /// Processes a payment using the PaymentService.
        /// </summary>
        /// <param name="amount">Amount to pay.</param>
        /// <param name="account">Account identifier.</param>
        /// <returns>True if payment succeeded, false otherwise.</returns>
        public bool ProcessPayment(decimal amount, string account)
        {
            return _paymentService.Pay(amount, account);
        }
    }
}
