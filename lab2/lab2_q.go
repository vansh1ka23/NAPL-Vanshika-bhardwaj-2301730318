package main

import (
	"fmt"
	"strings"
)

func Reverse(s string) string {
	res := ""
	for _, char := range s {
		res = string(char) + res 
	}
	return res
}

func CountVowels(s string) int {
	count := 0
	vowels := "aeiouAEIOU"
	for _, char := range s {
		if strings.ContainsRune(vowels, char) {
			count++
		}
	}
	return count
}

func Factorial(n int) int {
	if n <= 1 {
		return 1
	}
	return n * Factorial(n-1) 
}

func Power(base, exp int) int {
	res := 1
	for i := 0; i < exp; i++ {
		res *= base
	}
	return res
}

func main() {
	fmt.Println("=== Custom Go Package Demonstration ===\n")
	
	testStr := "Vanshika bhardwaj"
	fmt.Printf("Original String: \"%s\"\n", testStr)
	fmt.Printf("Reversed String: \"%s\"\n", Reverse(testStr))
	fmt.Printf("Number of Vowels: %d\n\n", CountVowels(testStr))

	fmt.Printf("Factorial of 5: %d\n", Factorial(5))
	fmt.Printf("3 raised to power 4: %d\n\n", Power(3, 4))

	fmt.Println("=======================================")
	fmt.Println("Name: Vanshika bhardwaj")
	fmt.Println("Roll No: 2301730318")
	fmt.Println("=======================================")
}
