package main

import (
	"encoding/json"
	"fmt"
	"log"
	"os"
	"time"
)

type ExecutionResult struct {
	ExecutionTimeMs int64 `json:"ExecutionTimeMs"`
}

func main() {
	startTime := time.Now()

	fmt.Printf("Process %s (ID: %d) started.\n", os.Args[0], os.Getpid())

	elapsed := time.Since(startTime)
	executionResult := ExecutionResult{elapsed.Milliseconds()}

	jsonData, err := json.Marshal(executionResult)
	if err != nil {
		log.Fatal(err)
	}

	fmt.Println(string(jsonData))

	time.Sleep(150 * time.Second)
}
