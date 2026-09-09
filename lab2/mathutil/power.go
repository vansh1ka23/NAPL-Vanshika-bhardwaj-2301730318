package mathutil

// Power calculates the base raised to the exponent power
func Power(base, exp int) int {
	res := 1
	for i := 0; i < exp; i++ {
		res *= base
	}
	return res
}
