extends VehicleBody3D

@export var max_steer = 0.8
@export var engine_force_value = 40.0

func _physics_process(delta):
	steering = move_toward(steering, Input.get_axis("right", "left") * max_steer, delta * 2.5)
	engine_force = Input.get_axis("back", "forward") * engine_force_value

	if Input.is_key_pressed(KEY_SPACE):
		brake = 2.0
	else:
		brake = 0.0