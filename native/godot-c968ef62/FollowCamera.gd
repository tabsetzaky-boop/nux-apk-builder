extends Camera3D

@export var target_path : NodePath
@onready var target = get_node(target_path)
@export var offset = Vector3(0, 3, -6)

func _process(delta):
	if target:
		var target_pos = target.global_transform.origin + target.global_transform.basis * offset
		global_transform.origin = global_transform.origin.lerp(target_pos, delta * 5.0)
		look_at(target.global_transform.origin + Vector3.UP)