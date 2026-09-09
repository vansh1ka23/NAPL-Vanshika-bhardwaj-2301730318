package mathutil

// Factorial calculates the factorial of a number
func Factorial(n int) int {
	if n <= 1 {
		return 1
	}
	return n * Factorial(n-1)
}
