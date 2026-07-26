# Load Balancer & Rate Limiter Simulation

A C# console app that simulates two core pieces of backend infrastructure — a **round-robin load balancer** and a **sliding-window rate limiter** — working together to distribute and gate incoming client requests.

## What it does

- Accepts a client ID from the console as a stand-in for an incoming request
- Runs it through a **rate limiter** first: each client is allowed a fixed number of requests within a rolling time window
- If allowed, the request is passed to a **load balancer**, which distributes it across a pool of servers in round-robin order
- If the client has exceeded their limit, the request is blocked and logged as such

## Why

A small educational project to demonstrate two common distributed-systems patterns without needing real servers or network calls:

- **Round-robin load balancing** — spreading requests evenly across a fixed set of backend servers
- **Sliding-window rate limiting** — tracking per-client request timestamps and rejecting requests once a client exceeds an allowed rate

## How it works

| Component | Responsibility |
|---|---|
| `Server` | Represents a single backend server; logs when it handles a request |
| `LoadBalancer` | Cycles through a list of `Server` instances in round-robin order |
| `RateLimiter` | Tracks a rolling window of request timestamps per client; allows or blocks based on a max-requests threshold |
| `Program` | Console UI loop tying it all together |

**Rate limiting logic:** each client has a queue of request timestamps. On every request, timestamps older than the configured time window are discarded. If the remaining count is still at or above the max allowed, the request is blocked — otherwise it's allowed and the new timestamp is recorded.

## Usage

Run the app, then enter client IDs at the prompt:

```
=== Load Balancer & Rate Limiting Simulation ===

Enter client ID (or 'exit'): alice
[Server 1] Handled request from alice

Enter client ID (or 'exit'): alice
[Server 2] Handled request from alice

Enter client ID (or 'exit'): alice
[Server 3] Handled request from alice

Enter client ID (or 'exit'): alice
[BLOCKED] alice has exceeded rate limit.
```

Type `exit` to quit.

### Default configuration

- **Servers:** 3 (round-robin)
- **Rate limit:** 3 requests per client per 10-second window

Both are configurable in `Main()` by changing the `servers` list and the `RateLimiter` constructor arguments.

## Notes / limitations

- Single-threaded simulation — `LoadBalancer` and `RateLimiter` are not thread-safe as written
- `RateLimiter` never evicts old client IDs from memory, so long-running use would grow its internal dictionary unbounded
- No persistence — all state resets when the app exits

## Possible extensions

- Add weighted or least-connections load balancing strategies
- Make the rate limiter thread-safe for concurrent request handling
- Persist stats or logs to a file or database
- Simulate server failures and health checks