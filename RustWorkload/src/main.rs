use rand::Rng;
use serde::Serialize;
use std::collections::HashMap;
use std::env;
use std::process;
use std::thread::sleep;
use std::time::{Duration, Instant};
use uuid::Uuid;

#[derive(Serialize)]
struct PersonStruct {
    #[serde(rename = "id")]
    id: Uuid,
    #[serde(rename = "firstName")]
    first_name: String,
    #[serde(rename = "lastName")]
    last_name: String,
    #[serde(rename = "age")]
    age: u32,
    #[serde(rename = "height")]
    height: f64,
    #[serde(rename = "isAdult")]
    is_adult: bool,
}

#[derive(Serialize)]
struct ExecutionResult {
    #[serde(rename = "ExecutionTimeMs")]
    execution_time_ms: u128,
}

fn main() {
    let start_time = Instant::now();
    let args: Vec<String> = env::args().collect();
    println!("Process {} (ID: {}) started.", args.get(0).unwrap_or(&"<unknown>".to_string()), process::id());

    let mut result = 0.0;
    for i in 0..i32::MAX {
        result += (i as f64).sqrt();
    }
    println!("{}", result);

    let mut rng = rand::rng();
    create_person_object_vector(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    create_person_object_map(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    create_person_object_json_vector(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    create_person_struct_vector(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    create_person_struct_map(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    create_person_struct_json_vector(1_000_000, &mut rng);
    trim_memory(1_024 * 1_024);

    let execution_result = ExecutionResult { execution_time_ms: start_time.elapsed().as_millis() };
    println!("{}", serde_json::to_string(&execution_result).unwrap());

    sleep(Duration::from_secs(5));
}

fn create_person_struct(random: &mut impl Rng) -> PersonStruct {
    PersonStruct {
        id: Uuid::new_v4(),
        first_name: Uuid::new_v4().to_string(),
        last_name: Uuid::new_v4().to_string(),
        age: random.random_range(1..=100),
        height: random.random_range(0.0..100.0),
        is_adult: random.random_bool(0.5),
    }
}

fn create_person_object(random: &mut impl Rng) -> Box<PersonStruct> {
    Box::new(create_person_struct(random))
}

fn create_person_object_vector(number_of_people: usize, random: &mut impl Rng) {
    let mut people = Vec::new();
    for _ in 0..number_of_people {
        people.push(create_person_object(random));
    }

    println!("Assigned {} person objects to a vector", people.len());
}

fn create_person_object_map(number_of_people: usize, random: &mut impl Rng) {
    let mut people_by_id = HashMap::new();
    for _ in 0..number_of_people {
        let person = create_person_object(random);
        people_by_id.insert(person.id, person);
    }

    println!("Assigned {} person objects to a map", people_by_id.len());
}

fn create_person_object_json_vector(number_of_people: usize, random: &mut impl Rng) {
    let mut people = Vec::new();
    for _ in 0..number_of_people {
        let person = serde_json::to_string(&create_person_object(random)).unwrap();
        people.push(person);
    }

    println!("Assigned {} JSON serialized person objects to a vector", people.len());
}

fn create_person_struct_vector(number_of_people: usize, random: &mut impl Rng) {
    let mut people = Vec::new();
    for _ in 0..number_of_people {
        people.push(create_person_struct(random));
    }

    println!("Assigned {} person structs to a vector", people.len());
}

fn create_person_struct_map(number_of_people: usize, random: &mut impl Rng) {
    let mut people_by_id = HashMap::new();
    for _ in 0..number_of_people {
        let person = create_person_struct(random);
        people_by_id.insert(person.id, person);
    }

    println!("Assigned {} person structs to a map", people_by_id.len());
}

fn create_person_struct_json_vector(number_of_people: usize, random: &mut impl Rng) {
    let mut people = Vec::new();
    for _ in 0..number_of_people {
        let person = serde_json::to_string(&create_person_struct(random)).unwrap();
        people.push(person);
    }

    println!("Assigned {} JSON serialized person structs to a vector", people.len());
}

#[cfg(target_os = "linux")]
unsafe extern "C" {
    fn malloc_trim(__pad: usize) -> std::os::raw::c_int;
}

#[cfg(target_os = "linux")]
fn trim_memory(pad: usize) {
    unsafe { malloc_trim(pad); }
}

#[cfg(not(target_os = "linux"))]
fn trim_memory(_: usize) {
    // noop on Windows
}