import random
import math

def generate_forest_assets(num_assets=500, watering_hole_center=(0, 0), max_radius=100):
    assets = []
    
    # Flora types
    FLORA = {
        "SAL_TREE": {"min_dist": 40, "max_dist": 100, "weight": 0.5},
        "BAMBOO": {"min_dist": 20, "max_dist": 60, "weight": 0.3},
        "TALL_GRASS": {"min_dist": 5, "max_dist": 30, "weight": 0.8},
    }

    for _ in range(num_assets):
        # Generate random polar coordinates
        angle = random.uniform(0, 2 * math.pi)
        dist = random.uniform(0, max_radius)
        
        # Calculate Cartesian coordinates
        x = watering_hole_center[0] + dist * math.cos(angle)
        z = watering_hole_center[1] + dist * math.sin(angle)
        
        # Determine asset type based on distance rules
        eligible_types = []
        for name, rules in FLORA.items():
            if rules["min_dist"] <= dist <= rules["max_dist"]:
                eligible_types.append(name)
        
        if eligible_types:
            asset_type = random.choice(eligible_types)
            assets.append({
                "type": asset_type,
                "position": (round(x, 2), 0, round(z, 2)),
                "rotation": round(random.uniform(0, 360), 2),
                "scale": round(random.uniform(0.8, 1.2), 2)
            })
            
    return assets

if __name__ == "__main__":
    forest_data = generate_forest_assets()
    print(f"Generated {len(forest_data)} assets.")
    # In a real scenario, this would be exported to JSON for Unity to consume.
    with open("forest_layout.json", "w") as f:
        import json
        json.dump(forest_data, f, indent=4)
