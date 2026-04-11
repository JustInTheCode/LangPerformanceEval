use serde::Serialize;
use std::env;
use std::process;
use std::time::{Duration, Instant};
use std::thread::sleep;

#[derive(Serialize)]
struct ExecutionResult {
    #[serde(rename = "ExecutionTimeMs")]
    execution_time_ms: u128,
}

fn main() {
    let start_time = Instant::now();
    let args: Vec<String> = env::args().collect();
    println!("Process {} (ID: {}) started.", args.get(0).unwrap_or(&"<unknown>".to_string()), process::id());

    let execution_result = ExecutionResult { execution_time_ms: start_time.elapsed().as_millis() };
    println!("{}", serde_json::to_string(&execution_result).unwrap());

    sleep(Duration::from_secs(150));
}