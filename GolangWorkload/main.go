package main

import (
	"encoding/json"
	"fmt"
	"log"
	"math"
	"math/rand"
	"os"
	"time"

	"github.com/google/uuid"
)

type PersonStruct struct {
	ID        uuid.UUID `json:"id"`
	FirstName string    `json:"firstName"`
	LastName  string    `json:"lastName"`
	Age       int       `json:"age"`
	Height    float64   `json:"height"`
	IsAdult   bool      `json:"isAdult"`
}

type ExecutionResult struct {
	ExecutionTimeMs int64 `json:"ExecutionTimeMs"`
}

func main() {
	startTime := time.Now()

	fmt.Printf("Process %s (ID: %d) started.\n", os.Args[0], os.Getpid())

	var result float64
	for i := 0; i < math.MaxInt32; i++ {
		result += math.Sqrt(float64(i))
	}
	fmt.Println(result)

	random := rand.New(rand.NewSource(time.Now().UnixNano()))
	CreatePersonObjectSlice(1_000_000, random)
	CreatePersonObjectMap(1_000_000, random)
	CreatePersonObjectJSONSlice(1_000_000, random)
	CreatePersonStructSlice(1_000_000, random)
	CreatePersonStructMap(1_000_000, random)
	CreatePersonStructJSONSlice(1_000_000, random)

	elapsed := time.Since(startTime)
	executionResult := ExecutionResult{elapsed.Milliseconds()}

	jsonData, err := json.Marshal(executionResult)
	if err != nil {
		log.Fatal(err)
	}

	fmt.Println(string(jsonData))

	time.Sleep(5 * time.Second)
}

func generateUUID() uuid.UUID {
	newUUID, err := uuid.NewRandom()
	if err != nil {
		log.Fatalf("Failed to generate UUID: %v", err)
	}
	return newUUID
}

func CreatePersonStruct(random *rand.Rand) PersonStruct {
	return PersonStruct{
		ID:        generateUUID(),
		FirstName: generateUUID().String(),
		LastName:  generateUUID().String(),
		Age:       random.Intn(100) + 1,
		Height:    random.Float64() * 100,
		IsAdult:   random.Intn(2) == 1,
	}
}

func CreatePersonObject(random *rand.Rand) *PersonStruct {
	person := CreatePersonStruct(random)
	return &person
}

func CreatePersonObjectSlice(n int, random *rand.Rand) {
	people := make([]*PersonStruct, 0)
	for i := 0; i < n; i++ {
		people = append(people, CreatePersonObject(random))
	}

	fmt.Printf("Assigned %d person objects to a slice\n", len(people))
}

func CreatePersonObjectMap(n int, random *rand.Rand) {
	peopleById := make(map[uuid.UUID]*PersonStruct)
	for i := 0; i < n; i++ {
		person := CreatePersonObject(random)
		peopleById[person.ID] = person
	}

	fmt.Printf("Assigned %d person objects to a map\n", len(peopleById))
}

func CreatePersonObjectJSONSlice(n int, random *rand.Rand) {
	people := make([]string, 0)
	for i := 0; i < n; i++ {
		jsonData, _ := json.Marshal(CreatePersonObject(random))
		people = append(people, string(jsonData))
	}

	fmt.Printf("Assigned %d JSON serialized person objects to a slice\n", len(people))
}

func CreatePersonStructSlice(n int, random *rand.Rand) {
	people := make([]PersonStruct, 0)
	for i := 0; i < n; i++ {
		people = append(people, CreatePersonStruct(random))
	}

	fmt.Printf("Assigned %d person structs to a slice\n", len(people))
}

func CreatePersonStructMap(n int, random *rand.Rand) {
	peopleById := make(map[uuid.UUID]PersonStruct)
	for i := 0; i < n; i++ {
		person := CreatePersonStruct(random)
		peopleById[person.ID] = person
	}

	fmt.Printf("Assigned %d person structs to a map\n", len(peopleById))
}

func CreatePersonStructJSONSlice(n int, random *rand.Rand) {
	people := make([]string, 0)
	for i := 0; i < n; i++ {
		jsonData, _ := json.Marshal(CreatePersonStruct(random))
		people = append(people, string(jsonData))
	}

	fmt.Printf("Assigned %d JSON serialized person structs to a slice\n", len(people))
}
