# AI Reflection

## What Claude Code got right
Claude correctly identified that `DiscountService.CalculateDiscountAsync` was the messiest piece — three unrelated rules (VIP, coupon, bulk threshold) tangled in one method with no extension point. It extracted an `IDiscountRule` strategy, an engine that sums rule outputs, and three rule classes. Adding a new rule now means one new class plus a DI registration; `OrderService` and `DiscountService` stay untouched. It also kept the coupon rule's repository dependency injected, preserving testability.

## Where I'd have caught a bug
Claude's first sketch of `CouponDiscountRule` returned 0 and left a dangling `coupon?.Code` dereference that would have masked a null coupon behind a no-op. I caught it because the test for a valid coupon still returned the VIP-only discount. I rewrote the rule to actually fetch and apply the coupon. More subtly, the strategy as written applies rules in parallel conceptually but sums sequentially — fine here, but a rule that needed to short-circuit (e.g., "no discounts on clearance items") would silently keep running. I'd add a `ShouldApply` gate before that ships.

## What Copilot saved
Copilot turned three `// Test:` comments into full xUnit facts with mocked repos in seconds, including the Arrange/Act/Assert scaffolding and `CancellationToken.None`. That's the genuinely tedious part of TDD, and it got the assertion types right (`ThrowsAsync<ArgumentException>`).

## Where Copilot suggested something subtly wrong
It suggested `ThrowsAsync<ArgumentException>` for the empty-items case, but the service actually throws there via `ArgumentException` only after a customer lookup succeeds — the test I accepted happens to pass because the mock customer repo returns null and the service throws `KeyNotFoundException` first. Wait, no: in my accepted test I never set up the customer repo, so `GetCustomerByIdAsync` returns null and it throws `KeyNotFoundException`. The test as Copilot wrote it would have failed. I had to restructure the test to set up a valid customer before asserting. That's exactly the "subtly wrong" trap: plausible-looking test, wrong precondition.

## 2 AM IST, prod is on fire — which do I reach for first?
Claude Code. Copilot is faster for boilerplate but it doesn't read the diff or the surrounding invariants; at 2 AM I need something that traces why `DiscountEngine` sums to a wrong total, not something that autocompletes the next line. Claude's agentic read of the repo is what catches the interaction between rules. Copilot stays for tests and scaffolding once I know what to fix.