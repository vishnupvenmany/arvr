import random

class HuntSimulator:
    def __init__(self):
        self.prey_states = ["Resting", "Grazing", "Alert", "Fleeing"]
        self.stealth_bonus = 0.6  # 60% reduction in detection radius
        
    def calculate_success_probability(self, prey_state, distance, is_in_tall_grass, tiger_speed):
        # Base probability based on state
        base_probs = {
            "Resting": 0.8,
            "Grazing": 0.6,
            "Alert": 0.3,
            "Fleeing": 0.05
        }
        
        prob = base_probs.get(prey_state, 0.1)
        
        # Distance factor (inverse)
        dist_factor = max(0, 1 - (distance / 50))
        prob *= dist_factor
        
        # Speed penalty for tiger (higher speed = more noise)
        speed_penalty = max(0, 1 - (tiger_speed / 5.0))
        prob *= speed_penalty
        
        # Stealth bonus
        if is_in_tall_grass:
            prob *= 1.5  # 50% increase in success if hidden
            
        return min(1.0, prob)

    def run_simulation(self, trials=100):
        results = {"Success": 0, "Failure": 0}
        for _ in range(trials):
            # Random scenario
            state = random.choice(self.prey_states)
            dist = random.uniform(5, 40)
            in_grass = random.choice([True, False])
            speed = random.uniform(0.5, 4.0)
            
            p = self.calculate_success_probability(state, dist, in_grass, speed)
            if random.random() < p:
                results["Success"] += 1
            else:
                results["Failure"] += 1
        return results

if __name__ == "__main__":
    sim = HuntSimulator()
    out = sim.run_simulation(1000)
    print(f"Simulation Results: {out}")
