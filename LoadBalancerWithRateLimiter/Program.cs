using System;
using System.Collections.Generic;
using System.Threading;

namespace LoadBalancerWithRateLimiter
{
    class Server
    {
        public int Id { get; }

        public Server(int id) => Id = id;

        public void HandleRequest(string clientId)
        {
            Console.WriteLine($"[Server {Id}] Handled request from {clientId}");
        }
    }

    class LoadBalancer
    {
        private readonly List<Server> _servers;
        private int _currentIndex = 0;

        public LoadBalancer(List<Server> servers)
        {
            _servers = servers;
        }

        public void DistributeRequest(string clientId)
        {
            var server = _servers[_currentIndex];
            server.HandleRequest(clientId);
            _currentIndex = (_currentIndex + 1) % _servers.Count;
        }
    }

    class RateLimiter
    {
        private readonly int _maxRequests;
        private readonly TimeSpan _timeWindow;
        private readonly Dictionary<string, Queue<DateTime>> _clientLogs = new();

        public RateLimiter(int maxRequests, TimeSpan timeWindow)
        {
            _maxRequests = maxRequests;
            _timeWindow = timeWindow;
        }

        public bool IsAllowed(string clientId)
        {
            if (!_clientLogs.ContainsKey(clientId))
                _clientLogs[clientId] = new Queue<DateTime>();

            var now = DateTime.UtcNow;
            var logs = _clientLogs[clientId];

            // Remove old requests
            while (logs.Count > 0 && now - logs.Peek() > _timeWindow)
                logs.Dequeue();

            if (logs.Count >= _maxRequests)
                return false;

            logs.Enqueue(now);
            return true;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Load Balancer & Rate Limiting Simulation ===");

            var servers = new List<Server>
            {
                new Server(1),
                new Server(2),
                new Server(3)
            };

            var balancer = new LoadBalancer(servers);
            var rateLimiter = new RateLimiter(maxRequests: 3, timeWindow: TimeSpan.FromSeconds(10));

            while (true)
            {
                Console.Write("\nEnter client ID (or 'exit'): ");
                var clientId = Console.ReadLine();

                if (clientId?.ToLower() == "exit")
                    break;

                if (rateLimiter.IsAllowed(clientId))
                {
                    balancer.DistributeRequest(clientId);
                }
                else
                {
                    Console.WriteLine($"[BLOCKED] {clientId} has exceeded rate limit.");
                }

                Thread.Sleep(500); // Optional delay for readability
            }
        }
    }
}