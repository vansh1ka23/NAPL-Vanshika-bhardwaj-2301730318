package main

import (
	"NAPL-Vanshika-bhardwaj-2301730318/lab2/mathutil"
	"NAPL-Vanshika-bhardwaj-2301730318/lab2/strop"
	"fmt"
)

func main() {
	fmt.Println("--- Lab 2 Code Execution ---")

	// Testing mathutil package
	fmt.Println("Addition (5 + 3):", mathutil.Add(5, 3))
	fmt.Println("Factorial of 5:", mathutil.Factorial(5))
	fmt.Println("Power (2^3):", mathutil.Power(2, 3))

	// Testing strop package
	text := "Hello Go Packages"
	fmt.Println("\nOriginal String:", text)
	fmt.Println("Reversed String:", strop.Reverse(text))
	fmt.Println("Vowel Count:", strop.CountVowels(text))
}
